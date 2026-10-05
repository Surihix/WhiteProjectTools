using WhiteProjectTools.Support.Structures;

namespace WhiteProjectTools.Support
{
    internal class SharedMethods
    {
        public static void ErrorInTask(string errorMsg)
        {
            throw new Exception($"Handled-Error: {errorMsg}");
        }

        public static TaskErrorException GetTaskErrorException(Exception ex)
        {
            string message;
            string kind;

            if (ex.Message.StartsWith("Handled-Error: "))
            {
                message = ex.Message.ToString().Replace("Handled-Error: ", "");
                kind = "Error";
            }
            else
            {
                message = ex.ToString();
                kind = "Exception";
            }

            return new TaskErrorException() { ErrorMsg = message, Kind = kind };
        }

        public static void IfFileExistsDel(string fileToDel)
        {
            if (File.Exists(fileToDel))
            {
                File.Delete(fileToDel);
            }
        }

        public static void IfDirExistsDel(string dirToDel)
        {
            if (Directory.Exists(dirToDel))
            {
                Directory.Delete(dirToDel, true);
            }
        }
    }
}