namespace WhiteProjectTools.WhiteArchiveManager.Support
{
    internal class LoggingMethods
    {
        public static bool IsOnThread = false;
        public static TextBox StatusTxtBoxObject { get; set; }

        private static readonly string NewLineChara = "\r\n";
        public static void LogStatus(string message)
        {
            if (StatusTxtBoxObject == null)
            {
                return;
            }

            if (IsOnThread)
            {
                StatusTxtBoxObject.Invoke(() =>
                {
                    var lines = StatusTxtBoxObject.Text.Split(NewLineChara);

                    if (lines.Length > 50)
                    {
                        StatusTxtBoxObject.Text = string.Join(NewLineChara, lines.Skip(lines.Length - 50));
                    }

                    StatusTxtBoxObject.AppendText($"{message}{NewLineChara}");
                });
            }
            else
            {
                StatusTxtBoxObject.AppendText($"{message}{NewLineChara}");
            }
        }
    }
}