using Jint;

namespace AoPengCustomPlugin
{
    /// <summary>
    /// 直接执行脚本的示例
    /// </summary>
    public class MyJavaScriptLock
    {
        private string _javascriptText = @"function add(a, b) {
                                                return a + b;
                                            }";

        private readonly Engine _engine;

        public MyJavaScriptLock()
        {

            // 创建引擎并执行脚本
            _engine = new Engine()
                .Execute(_javascriptText); // 执行后，函数已挂载到全局
        }

        public double Add(double a, double b)
        {
            // 调用 JS 函数
            var result = _engine.Invoke("add", a, b);
            return result.AsNumber();
        }

    }
}
