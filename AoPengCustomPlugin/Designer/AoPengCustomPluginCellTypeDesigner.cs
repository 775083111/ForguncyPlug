using AoPengCustomPlugin.Designer.DrawingControl;
using GrapeCity.Forguncy.CellTypes;
using System.Windows;

namespace AoPengCustomPlugin.Designer
{
    public class AoPengCustomPluginCellTypeDesigner : CellTypeDesigner<AoPengCustomPluginCellType>
    {
        public override FrameworkElement GetDrawingControl(ICellInfo cellInfo, IDrawingHelper drawingHelper)
        {
            return new AoPengCustomPluginCellTypeDrawingControl(this.CellType, cellInfo, drawingHelper);
        }
    }
}
