using GrapeCity.Forguncy.CellTypes;
using GrapeCity.Forguncy.Plugin;
using System;
using System.ComponentModel;

namespace AoPengCustomPlugin
{
    [Icon("pack://application:,,,/AoPengCustomPlugin;component/Resources/Icon.png")]
    [Designer("AoPengCustomPlugin.Designer.AoPengCustomPluginCellTypeDesigner, AoPengCustomPlugin")]
    public class AoPengCustomPluginCellType : CellType
    {
        public string MyProperty { get; set; } = "AoPengCustomPlugin";

        public override string ToString()
        {
            return "傲鹏软件插件A单元格";
        }
    }
}
