using GrapeCity.Forguncy.Commands;
using GrapeCity.Forguncy.Plugin;

using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace AoPengCustomPlugin
{

    [Icon("pack://application:,,,/AoPengCustomPlugin;component/Resources/Icon.png")]
    [Designer("AoPengCustomPlugin.Designer.AoPengCustomPluginServerCommandDesigner, AoPengCustomPlugin")]
    public class AoPengPdaServerCommand : Command, ICommandExecutableInServerSideAsync
    {

        [DatabaseConnectionSelectorProperty]
        public string Connection { get; set; }

        [DisplayName("采购单号")]
        public string OrderId { get; set; }

        [DisplayName("供应商名称")]
        public string Supplier { get; set; }

        [DisplayName("采购明细")]
        public string PurchaseDetail { get; set; }


        [ResultToProperty]
        [DisplayName("处理结果")]
        public string ResultTo { get; set; } = "插件处理结果";

        [ResultToProperty]
        [DisplayName("返回码")]
        public string ResultCode { get; set; }


        public async Task<ExecuteResult> ExecuteAsync(IServerCommandExecuteContext dataContext)
        {
            //获取数据库链接字符串
            var dataAccess = dataContext.DataAccess;
            var connectionStr = dataAccess.GetConnectionStringByID(Connection);

            if (OrderId.StartsWith("="))
            {
                OrderId = OrderId.Substring(1);
            }
            if (Supplier.StartsWith("="))
            {
                Supplier = Supplier.Substring(1);
            }
            if (PurchaseDetail.StartsWith("="))
            {
                PurchaseDetail = PurchaseDetail.Substring(1);
            }


            dataContext.Parameters.TryGetValue(OrderId, out var orderId);
            dataContext.Parameters.TryGetValue(Supplier, out var supplier);
            dataContext.Parameters.TryGetValue(PurchaseDetail, out var purchaseDetail);



            PurchaseOrderData purchaseOrderData = new PurchaseOrderData
            {
                OrderId = orderId.ToString(),
                Supplier = supplier.ToString(),
                PurchaseDetail = purchaseDetail.ToString()
            };



            //gcmcp_24c6e3d6-fa61-4820-8ebe-c47082b526d3_tdz3dXuVmAdBu_6-8jlxe3ff2l10qLnXTarvwfSIs7M

            dataContext.Parameters[ResultCode] = "0";
            dataContext.Parameters[ResultTo] = $"成功::: OrderId:{purchaseOrderData.OrderId} ,Supplier:{purchaseOrderData.Supplier} ,PurchaseDetail:{purchaseOrderData.PurchaseDetail} , connectionStr:{connectionStr} ";


            return new ExecuteResult();
        }

        public override string ToString()
        {
            return "AoPengPdaPlugin";
        }

        public override CommandScope GetCommandScope()
        {
            return CommandScope.ExecutableInServer;
        }
    }



    public class PurchaseOrderData : ObjectPropertyBase
    {
        /// <summary>
        /// 单号
        /// </summary>
        [Required]
        public string OrderId { get; set; }

        /// <summary>
        /// 供应商名称
        /// </summary>
        [Required]
        public string Supplier { get; set; }

        /// <summary>
        /// 表格数据：这是一个被序列化为字符串的 JSON 数组
        /// </summary>
        [Required]
        public string PurchaseDetail { get; set; }
    }

    /// <summary>
    /// 表格数据内部的详细实体类（用于二次反序列化）
    /// </summary>
    public class TableItem
    {
        public string 物料编号 { get; set; }
        public string 名称 { get; set; }
        public int 采购数量 { get; set; }
        public object 条码 { get; set; } // 可能是 null
        public object 规格 { get; set; } // 可能是 null

        /// <summary>
        /// 整包数据也是一个嵌套的 JSON 字符串
        /// </summary>
        public string 整包数据 { get; set; }

        public object 封包 { get; set; } // 可能是 null
        public string 批号 { get; set; }
        public int 到货数量 { get; set; }
    }

    /// <summary>
    /// 整包数据内部的实体类
    /// </summary>
    public class PackageItem
    {
        public string code { get; set; }
        public List<string> items { get; set; }
    }
}
