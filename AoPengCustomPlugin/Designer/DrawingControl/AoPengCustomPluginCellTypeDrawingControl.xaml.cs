using GrapeCity.Forguncy.CellTypes;
using System.Windows.Controls;

namespace AoPengCustomPlugin.Designer.DrawingControl
{
    public partial class AoPengCustomPluginCellTypeDrawingControl : UserControl
    {
        public AoPengCustomPluginCellTypeDrawingControl(AoPengCustomPluginCellType cellType, ICellInfo cellInfo, IDrawingHelper drawingHelper)
        {
            this.DataContext = new AoPengCustomPluginCellTypeDrawingControlViewModel(cellType, cellInfo, drawingHelper);

            InitializeComponent();
        }

        public class AoPengCustomPluginCellTypeDrawingControlViewModel
        {
            AoPengCustomPluginCellType _cellType;
            ICellInfo _cellInfo;
            IDrawingHelper _drawingHelper;
            public AoPengCustomPluginCellTypeDrawingControlViewModel(AoPengCustomPluginCellType cellType, ICellInfo cellInfo, IDrawingHelper drawingHelper)
            {
                _cellType = cellType;
                _cellInfo = cellInfo;
                _drawingHelper = drawingHelper;
            }
            public string Text { get => _cellType.ToString(); }
        }
    }
}
