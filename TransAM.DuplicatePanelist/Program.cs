using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.SqlServer.Dts.Runtime;
using System.Configuration;
using NLog;

namespace TransAM.DuplicatePanelist
{
    class Program
    {
        static void Main(string[] args)
        {
            Start(args);
        }

        private static void Start(string[] args)
        {
            TransAM.DuplicatePanelist.Logging.NLog.ClassLogger.Info("Started");
            Application app = new Application();
            #region Remain packages
            Package _objPackage = null;
            try
            {
                MyEventListener eventListener = new MyEventListener();
                //Load DTSX
                _objPackage = app.LoadPackage(ConfigurationManager.AppSettings["PackagePath"] + "duplicate_panelist.dtsx", eventListener);

                //Global Package Variable
                Variables _objVariables = _objPackage.Variables;
                _objVariables["posgre_connection"].Value = System.Configuration.ConfigurationManager.AppSettings["TransAMConnectionString"].ToString();
                //_objVariables["sql_conn_trans_am_job"].Value = System.Configuration.ConfigurationManager.AppSettings["TransAMConnectionString"].ToString();
                _objVariables["sftp_path"].Value = System.Configuration.ConfigurationManager.AppSettings["Sftp_Path"].ToString();
                _objVariables["folder_path"].Value = System.Configuration.ConfigurationManager.AppSettings["Folder_Path"].ToString();
                //_objVariables["mongo_connection"].Value = System.Configuration.ConfigurationManager.AppSettings["Package_MongoConnectionString"].ToString();

                //Execute DTSX.
                DTSExecResult results = _objPackage.Execute();
                if (results == Microsoft.SqlServer.Dts.Runtime.DTSExecResult.Failure)
                {
                    string err = "";
                    foreach (Microsoft.SqlServer.Dts.Runtime.DtsError local_DtsError in _objPackage.Errors)
                    {
                        string error = local_DtsError.Description.ToString();
                        err = err + error;
                        TransAM.DuplicatePanelist.Logging.NLog.ClassLogger.Error("duplicate_panelist.dtsx" + "- PackageExecutionError|" + error);

                    }
                    
                }
                if (results == Microsoft.SqlServer.Dts.Runtime.DTSExecResult.Success)
                {
                    TransAM.DuplicatePanelist.Logging.NLog.ClassLogger.Info("duplicate_panelist.dtsx" + "-PackageExecutionSuccess|");
                    
                }

                
            }
            catch (Exception ex)
            {
                TransAM.DuplicatePanelist.Logging.NLog.ClassLogger.Error("duplicate_panelist.dtsx" + "-PackageExecutionError|" + ex.ToString());
                
            }
            finally
            {
                _objPackage.Dispose();
                _objPackage = null;
            }
            #endregion
        }
    }

    public class MyEventListener : DefaultEvents
    {
        public override bool OnError(DtsObject source, int errorCode, string subComponent,
          string description, string helpFile, int helpContext, string idofInterfaceWithError)
        {
            return false;
        }
    }
}
