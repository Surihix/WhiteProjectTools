using System.Runtime.InteropServices;

/// <summary>
/// Provides few methods for Stream class.
/// </summary>
public static class StreamHelpers
{
    /// <summary>
    /// Reads a specific amount of bytes from the current stream 
    /// and writes them to another stream.
    /// </summary>
    /// <param name="outStream">The stream to which the contents of the current stream will be copied.</param>
    /// <param name="size">The amount of bytes to read.</param>
    /// <param name="showProgress">Show the amount of data read during the process in percentage.</param>
    public static void CopyStreamTo(this Stream inStream, Stream outStream, long size, bool showProgress)
    {
        int bufferSize = 81920;
        long amountRemaining = size;
        var copyArray = new byte[bufferSize];
        long amountCopied = 0;
        decimal currentAmount;

        while (amountRemaining > 0)
        {
            long readAmount = Math.Min(bufferSize, amountRemaining);

            _ = inStream.Read(copyArray, 0, (int)readAmount);
            outStream.Write(copyArray, 0, (int)readAmount);

            amountRemaining -= readAmount;

            amountCopied += readAmount;

            if (showProgress)
            {
                currentAmount = Math.Round(((decimal)amountCopied / size) * 100);
                Console.Write("\r{0}", "Copied " + currentAmount + "%");
            }
        }
    }

    /// <summary>
    /// Pads null bytes into a stream to make its size divisble by a pad value. 
    /// ensure that the stream is safe for appending data.
    /// </summary>
    /// <param name="padValue">.</param>
    public static void PadStream(this Stream stream, long padValue)
    {
        long remainderCheck;

        if ((remainderCheck = stream.Length % padValue) != 0)
        {
            var paddingData = new byte[padValue - remainderCheck];
            stream.Write(paddingData, 0, paddingData.Length);
        }
    }

    /// <summary>
    /// Reads byte values from a stream to a struct.
    /// </summary>
    /// <returns>
    /// A Struct with values assigned to each member.
    /// </returns>
    /// <param name="isBigEndian">Indicates whether the bytes are read in Big Endian.</param>
    public static T ReadToStruct<T>(this Stream stream, bool isBigEndian) where T : new()
    {
        var buffer = new byte[Marshal.SizeOf(typeof(T))];
        _ = stream.Read(buffer, 0, buffer.Length);

        if (isBigEndian)
        {
            var fields = typeof(T).GetFields();
            var index = 0;
            byte[] swapBuffer;

            foreach (var field in fields)
            {
                switch (field.FieldType.Name)
                {
                    case "SByte":
                    case "Byte":
                        index++;
                        break;

                    case "Int16":
                    case "UInt16":
                        swapBuffer = new byte[2];
                        Array.ConstrainedCopy(buffer, index, swapBuffer, 0, 2);
                        Array.Reverse(swapBuffer);
                        Array.ConstrainedCopy(swapBuffer, 0, buffer, index, 2);
                        index += 2;
                        break;

                    case "Int32":
                    case "UInt32":
                    case "Single":
                        swapBuffer = new byte[4];
                        Array.ConstrainedCopy(buffer, index, swapBuffer, 0, 4);
                        Array.Reverse(swapBuffer);
                        Array.ConstrainedCopy(swapBuffer, 0, buffer, index, 4);
                        index += 4;
                        break;

                    case "Int64":
                    case "UInt64":
                    case "Double":
                        swapBuffer = new byte[8];
                        Array.ConstrainedCopy(buffer, index, swapBuffer, 0, 8);
                        Array.Reverse(swapBuffer);
                        Array.ConstrainedCopy(swapBuffer, 0, buffer, index, 8);
                        index += 8;
                        break;
                }
            }
        }

        var handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
        var structRead = (T)Marshal.PtrToStructure(handle.AddrOfPinnedObject(), typeof(T));
        handle.Free();

        return structRead;
    }
}