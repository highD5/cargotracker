using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CommonUtility
{
    public class PageVisibility
    {
        static PageVisibility()
        {
            //Reading Xml fil
            ReadXmlFile();
        }
        public static Dictionary<string, List<ControllerAndAction>> RestrictedPages
        {
            get; private set;
        }
        public static void ReadXmlFile()
        {
            string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Contents", "Files", "pageAcessXml.xml");
            if (System.IO.File.Exists(path))
            {
                XDocument doc = XDocument.Load(path);
                RestrictedPages = new Dictionary<string, List<ControllerAndAction>>();
                foreach (XElement ele in doc.Root.Elements())
                {
                    List<ControllerAndAction> restrictePages = new List<ControllerAndAction>();
                    foreach (XElement restrictedPageEle in ele.Elements())
                    {
                        string controller = restrictedPageEle.Attribute("Controller").Value;
                        string action = restrictedPageEle.Attribute("Action").Value;
                        restrictePages.Add(new ControllerAndAction(controller, action));
                    }
                    RestrictedPages.Add(ele.Name.ToString(), restrictePages);
                }
            }
        }
        public static bool IsPageRestricted(string remoteOrAdmin, string controller, string action)
        {
            bool res = false;
           
            if (remoteOrAdmin != null && controller != null && action != null && RestrictedPages.Count > 0 && RestrictedPages.ContainsKey(remoteOrAdmin))
            {
                controller = controller.ToLower();
                action = action.ToLower();
                res = RestrictedPages[remoteOrAdmin].Any(p => p.Controller.ToLower() == controller && p.Action.ToLower() == action);
            }
            return res;
        }
        public struct ControllerAndAction
        {
            public ControllerAndAction(string controllerName, string actionMethodName)
            {
                Controller = controllerName;
                Action = actionMethodName;
            }
            public String Controller { get; set; }
            public String Action { get; set; }
        }
    }
}
