using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;

namespace InventaPro.Helpers
{
    /// <summary>
    /// مساعد لتحميل البيانات بشكل غير متزامن (Lazy Loading)
    /// يستخدم BackgroundWorker لتحميل البيانات في الخلفية
    /// </summary>
    public class AsyncDataLoader
    {
        private BackgroundWorker worker;
        private ProgressBar progressBar;
        private Control targetControl;
        private bool isLoading = false;

        /// <summary>
        /// هل يتم التحميل حالياً؟
        /// </summary>
        public bool IsLoading => isLoading;

        /// <summary>
        /// حدث يُطلق عند بدء التحميل
        /// </summary>
        public event EventHandler LoadingStarted;

        /// <summary>
        /// حدث يُطلق عند انتهاء التحميل
        /// </summary>
        public event EventHandler<DataLoadedEventArgs> LoadingCompleted;

        /// <summary>
        /// حدث يُطلق عند حدوث خطأ
        /// </summary>
        public event EventHandler<ErrorEventArgs> LoadingError;

        public AsyncDataLoader()
        {
            worker = new BackgroundWorker();
            worker.WorkerReportsProgress = true;
            worker.WorkerSupportsCancellation = true;
        }

        /// <summary>
        /// تحميل البيانات بشكل غير متزامن
        /// </summary>
        /// <param name="loadDataFunc">دالة تحميل البيانات</param>
        /// <param name="progressBar">شريط التقدم (اختياري)</param>
        /// <param name="targetControl">العنصر المستهدف لتعطيله أثناء التحميل (اختياري)</param>
        public void LoadAsync(Func<object> loadDataFunc, ProgressBar progressBar = null, Control targetControl = null)
        {
            if (isLoading)
            {
                return; // تجاهل إذا كان التحميل جارياً
            }

            this.progressBar = progressBar;
            this.targetControl = targetControl;

            // إعداد BackgroundWorker
            worker.DoWork += (s, e) =>
            {
                try
                {
                    e.Result = loadDataFunc();
                }
                catch (Exception ex)
                {
                    e.Result = ex;
                }
            };

            worker.RunWorkerCompleted += (s, e) =>
            {
                isLoading = false;

                // إخفاء شريط التقدم
                if (progressBar != null && !progressBar.IsDisposed)
                {
                    progressBar.Invoke((MethodInvoker)delegate
                    {
                        progressBar.Visible = false;
                        progressBar.Style = ProgressBarStyle.Continuous;
                    });
                }

                // تفعيل العنصر المستهدف
                if (targetControl != null && !targetControl.IsDisposed)
                {
                    targetControl.Invoke((MethodInvoker)delegate
                    {
                        targetControl.Enabled = true;
                    });
                }

                // التحقق من النتيجة
                if (e.Result is Exception ex)
                {
                    LoadingError?.Invoke(this, new ErrorEventArgs(ex));
                }
                else
                {
                    LoadingCompleted?.Invoke(this, new DataLoadedEventArgs(e.Result));
                }
            };

            // بدء التحميل
            isLoading = true;
            LoadingStarted?.Invoke(this, EventArgs.Empty);

            // إظهار شريط التقدم
            if (progressBar != null && !progressBar.IsDisposed)
            {
                progressBar.Invoke((MethodInvoker)delegate
                {
                    progressBar.Visible = true;
                    progressBar.Style = ProgressBarStyle.Marquee;
                });
            }

            // تعطيل العنصر المستهدف
            if (targetControl != null && !targetControl.IsDisposed)
            {
                targetControl.Invoke((MethodInvoker)delegate
                {
                    targetControl.Enabled = false;
                });
            }

            worker.RunWorkerAsync();
        }

        /// <summary>
        /// إلغاء التحميل
        /// </summary>
        public void Cancel()
        {
            if (isLoading && worker.IsBusy)
            {
                worker.CancelAsync();
            }
        }

        /// <summary>
        /// تنظيف الموارد
        /// </summary>
        public void Dispose()
        {
            if (worker != null)
            {
                if (worker.IsBusy)
                {
                    worker.CancelAsync();
                }
                worker.Dispose();
                worker = null;
            }
        }
    }

    /// <summary>
    /// معلومات البيانات المحملة
    /// </summary>
    public class DataLoadedEventArgs : EventArgs
    {
        public object Data { get; }

        public DataLoadedEventArgs(object data)
        {
            Data = data;
        }
    }

    /// <summary>
    /// معلومات الخطأ
    /// </summary>
    public class ErrorEventArgs : EventArgs
    {
        public Exception Exception { get; }

        public ErrorEventArgs(Exception exception)
        {
            Exception = exception;
        }
    }
}
