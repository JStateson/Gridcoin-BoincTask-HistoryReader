using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BTHistoryReader
{
    public partial class InfoForm : Form
    {

        public List<cKnownProjApps> KnownProjApps;
        public BTHistory btf;

        private string strHardwareFile= "Hardware.xml";
        private XDocument HardwareDoc;
        private TreeNode HardwareRoot;

        public enum eShowType
        {
            eShowAllcol = 0,    // only one shown as collapsed (default)
            eShowAllexp = 1,    // these must match the "tag" in radio button
            eShowHis = 2,
            eShowUnk = 3,
            eShowStats = 4
        }
        public TreeNode mainNode;

        public static eShowType ShowType = eShowType.eShowAllcol;

        public InfoForm(Form refForm, ref List<string> strSystems)
        {
            InitializeComponent();
            int n = strSystems.Count;
            if(n > 0)
            {
                CompareHistories ch = (CompareHistories)refForm;
                strHardwareFile = ch.strHardwareFile;
                InitHardware();
                foreach (string s in strSystems)
                    AddHardwareSystem(s);
                gb_Reveal.Enabled = false;
                return;
            }
            InitHardware();
            ShowHardwareTree();
            btf = (BTHistory)refForm;
            KnownProjApps = btf.KnownProjApps;
            mainNode = new TreeNode();
            mainNode.Text = btf.CurrentSystem;
            tv_projapps.Nodes.Add(mainNode);
            GetTreeLayout();
            ShowTree();
        }

        public void ShowTree()
        {
            int i = 1;
            TreeNode n, c, dn;
            foreach (cKnownProjApps kpa in KnownProjApps)
            {
                if (kpa.nAppsUsed == 0 && ShowType==eShowType.eShowHis)  // do not show unused projects
                    continue;
                if (ShowType == eShowType.eShowUnk)
                {
                    if(!kpa.bIsUnknown)
                    {
                        if (!kpa.bContainsUnknownApps)
                            continue;
                    }
                }
                n = new TreeNode();
                n.Name = i.ToString(); ;
                n.Text = kpa.ProjName;
                if (kpa.bIsUnknown)
                {
                    n.ForeColor = System.Drawing.Color.Red;
                }
                else n.ForeColor = System.Drawing.Color.DarkBlue;
                foreach (cAppName appName in kpa.KnownApps)
                {
                    if (appName.nAppEntries == 0 &&
                        ((ShowType == eShowType.eShowHis) || (ShowType == eShowType.eShowStats))) // do not show unused apps
                        continue;
                    c = new TreeNode();
                    c.Text ="$" + appName.AppCredit.ToString() +"$-" + appName.Name;
                    if (appName.nAppEntries > 0)     // http://www.99colors.net/dot-net-colors
                    {
                        if (appName.bIsUnknown)
                        {
                            c.ForeColor = System.Drawing.Color.Red;
                        }
                        else c.ForeColor = System.Drawing.Color.DarkBlue;
                        if(ShowType == eShowType.eShowStats)
                        {
                            if (appName.bNoResults)
                                continue;
                            c.Text += " [" + appName.strAvgStd + "]";
                        }
                        else
                        {
                            c.Text += " (" + appName.nAppEntries.ToString() + ")";
                        }
                    }
                    foreach (cNameValue nv in appName.DataName.DataNameInfo)
                    {
                        dn = new TreeNode();
                        dn.Text = nv.DataName + " (" + nv.SizeGroup.ToString() + ")" ;
                        dn.ForeColor = Color.ForestGreen;
                        c.Nodes.Add(dn);
                    }
                    n.Nodes.Add(c);
                }
                tv_projapps.Nodes.Add(n);
            }
            if (ShowType == eShowType.eShowAllcol)
                mainNode.Collapse(true);
            else
            {
                foreach (TreeNode node in tv_projapps.Nodes)
                {
                    node.Expand();
                    foreach (TreeNode subnode in node.Nodes)
                        subnode.Expand();
                }
            }
        }

        public void RevealApps()
        {
            GetTreeLayout();
            tv_projapps.Nodes.Clear();
            ShowTree();
        }

        public void GetTreeLayout()
        {
            foreach (RadioButton rb in gb_Reveal.Controls)
            {
                if (rb.Checked)
                {
                    ShowType = (eShowType)Convert.ToInt32(rb.Tag.ToString());
                    break;
                }
            }
        }

        private void rbShowAll_CheckedChanged(object sender, EventArgs e)
        {
            RevealApps();
        }

        private void rbShowHis_CheckedChanged(object sender, EventArgs e)
        {
            RevealApps();
        }

        private void rbShowUnk_CheckedChanged(object sender, EventArgs e)
        {
            RevealApps();
        }

        private void rbShowStats_CheckedChanged(object sender, EventArgs e)
        {
            RevealApps();
        }

        private void rbExpandAll_CheckedChanged(object sender, EventArgs e)
        {
            RevealApps();
        }

        private void InitHardware()
        {
            if (File.Exists(strHardwareFile))
                HardwareDoc = XDocument.Load(strHardwareFile);
            else
                HardwareDoc = new XDocument(
                    new XElement("Hardware"));
            MessageBox.Show(Directory.GetCurrentDirectory());
            //tv_Hardware.Nodes.Clear();

            HardwareRoot = tv_Hardware.Nodes.Add("BOINC Systems");
            HardwareRoot.Expand();
        }

        private void ShowHardwareTree()
        {
            HardwareRoot.Nodes.Clear();

            foreach (XElement sys in HardwareDoc.Root.Elements("System"))
            {
                string strSysName = (string)sys.Attribute("Name");

                TreeNode node = HardwareRoot.Nodes.Add(
                    strSysName, strSysName);

                node.Tag = sys;

                int i = 0;

                foreach (XElement gpu in sys.Elements("GPU"))
                {
                    TreeNode g = node.Nodes.Add(
                        $"GPU {i++}: {gpu.Value}");

                    g.Tag = gpu;
                }
            }
        }

        private void AddHardwareSystem(string strSysName)
        {
            // Do not add the system twice
            if (HardwareRoot.Nodes.ContainsKey(strSysName))
                return;

            TreeNode node = HardwareRoot.Nodes.Add(
                strSysName, strSysName);

            // Look for the system in the XML file
            XElement sys = HardwareDoc.Root
                .Elements("System")
                .FirstOrDefault(x =>
                    (string)x.Attribute("Name") == strSysName);

            if (sys == null)
            {
                sys = new XElement("System",
                    new XAttribute("Name", strSysName));

                HardwareDoc.Root.Add(sys);
            }

            node.Tag = sys;

            int i = 0;

            foreach (XElement gpu in sys.Elements("GPU"))
            {
                TreeNode g = node.Nodes.Add(
                    $"GPU {i++}: {gpu.Value}");

                g.Tag = gpu;
            }

            HardwareRoot.Expand();
        }

        private TreeNode GetSelectedSystem()
        {
            TreeNode node = tv_Hardware.SelectedNode;

            if (node == null || node == HardwareRoot)
                return null;

            if (node.Parent == HardwareRoot)
                return node;

            return node.Parent;
        }

        private void btn_AddGPU_Click(object sender, EventArgs e)
        {
            TreeNode sys = GetSelectedSystem();

            string strGPU = tb_GPU.Text.Trim();

            if (sys == null || strGPU.Length == 0)
                return;

            XElement gpu = new XElement("GPU", strGPU);

            ((XElement)sys.Tag).Add(gpu);

            TreeNode node = sys.Nodes.Add(
                $"GPU {sys.Nodes.Count}: {strGPU}");

            node.Tag = gpu;

            sys.Expand();
            tv_Hardware.SelectedNode = node;

            tb_GPU.Clear();
        }

        private void btn_DeleteGPU_Click(object sender, EventArgs e)
        {
            TreeNode node = tv_Hardware.SelectedNode;

            if (node == null)
                return;

            if (!(node.Tag is XElement gpu))
                return;

            if (gpu.Name != "GPU")
                return;

            TreeNode sys = node.Parent;

            gpu.Remove();
            node.Remove();

            RenumberGPUs(sys);
        }

        private void RenumberGPUs(TreeNode sys)
        {
            int i = 0;

            foreach (TreeNode node in sys.Nodes)
            {
                if (node.Tag is XElement gpu &&
                    gpu.Name == "GPU")
                {
                    node.Text = $"GPU {i++}: {gpu.Value}";
                }
            }
        }

        private void btn_RenameGPU_Click(object sender, EventArgs e)
        {
            TreeNode node = tv_Hardware.SelectedNode;

            if (node == null)
                return;

            if (!(node.Tag is XElement gpu))
                return;

            if (gpu.Name != "GPU")
                return;

            string strGPU = tb_GPU.Text.Trim();

            if (strGPU.Length == 0)
                return;

            gpu.Value = strGPU;

            RenumberGPUs(node.Parent);
        }

        private void btn_SaveHardware_Click(
    object sender, EventArgs e)
        {
            HardwareDoc.Save(strHardwareFile);
        }
    }
}
