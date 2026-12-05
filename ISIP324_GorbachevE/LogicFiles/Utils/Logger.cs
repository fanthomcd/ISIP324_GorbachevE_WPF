using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP324_GorbachevE.LogicFiles.Utils
{
    public class Logger : Notifier
    {
        // Единый экземпляр логгера для всего приложения
        public static Logger Instance { get; } = new Logger();

        private string _statusText = "Ожидание...\n";
        public string StatusText
        {
            get => _statusText;
            set
            {
                _statusText = value;
                OnPropertyChanged();
            }
        }

        // Оставляем метод статическим, чтобы вызывать Logger.Log(...) откуда угодно
        public static void Log(string chto)
        {
            Instance.StatusText += chto + "\n";
        }
    }
}
