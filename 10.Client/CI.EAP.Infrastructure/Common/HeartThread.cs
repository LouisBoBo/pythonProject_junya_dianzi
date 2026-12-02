using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Threading;

namespace CI.EAP.Infrastructure
{
    public class HeartThread
    {
        private int heart = 20;
        public HeartThread()
        {
            heart = GetHeart();
        }
        /// <summary>
        /// 心跳线程
        /// </summary>
        public void StartHearThread()
        {
            Thread t = new Thread(new ThreadStart(Hearting));

            t.IsBackground = true;
            t.Start();
        }

        private void Hearting()
        {

            while (true)
            {
                try
                {
                    FileHelper.WriteTextToFile(AppDomain.CurrentDomain.BaseDirectory, "heart.txt", DateTime.Now.ToString());

                }
                catch (Exception ex)
                {
                    LogHelper.Error(ex.Message);
                    LogHelper.Error(ex.StackTrace);
                }

                Thread.Sleep(heart * 1000);
            }
        }

        private int GetHeart()
        {
            try
            {
                int heart = int.Parse(System.Configuration.ConfigurationManager.AppSettings["TxtHeart"]);
                return heart;
            }
            catch
            {
                return 20;
            }

        }
    }
}
