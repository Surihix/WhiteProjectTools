namespace WhiteProjectTools.WhiteImageViewer
{
    public partial class IMGBLoadForm : Form
    {
        public string Platform;
        public byte[] HeaderBlockData = new byte[32];
        private uint MipSize = 0;
        public IMGBLoadForm(string imgbFile)
        {
            InitializeComponent();
            MipSize = (uint)new FileInfo(imgbFile).Length;
            PlatformComboBox.SelectedIndex = 0;
            FormatComboBox.SelectedIndex = 0;
            TypeComboBox.SelectedIndex = 0;
            WidthNumUpDown.Value = 16;
            HeightNumUpDown.Value = 16;
        }

        private void AssignSettings()
        {
            using (var headerWriter = new BinaryWriter(new MemoryStream(HeaderBlockData)))
            {
                headerWriter.Write(System.Text.Encoding.ASCII.GetBytes("GTEX"));
                headerWriter.Write((byte)3);

                switch (PlatformComboBox.SelectedIndex)
                {
                    case 0:
                        headerWriter.Write((byte)1);
                        break;

                    case 1:
                        headerWriter.Write((byte)2);
                        break;

                    case 2:
                        headerWriter.Write((byte)3);
                        break;
                }

                switch (FormatComboBox.SelectedIndex)
                {
                    case 0:
                        headerWriter.Write((byte)24);
                        break;

                    case 1:
                        headerWriter.Write((byte)25);
                        break;

                    case 2:
                        headerWriter.Write((byte)26);
                        break;

                    case 3:
                        headerWriter.Write((byte)4);
                        break;

                    case 4:
                        headerWriter.Write((byte)5);
                        break;
                }

                headerWriter.Write((byte)1);
                headerWriter.Write((byte)2);

                switch (TypeComboBox.SelectedIndex)
                {
                    case 0:
                        headerWriter.Write((byte)0);
                        break;

                    case 1:
                        headerWriter.Write((byte)4);
                        break;
                }

                headerWriter.WriteBytesUInt16((ushort)WidthNumUpDown.Value, true);
                headerWriter.WriteBytesUInt16((ushort)HeightNumUpDown.Value, true);
                headerWriter.WriteBytesUInt16(1, true);
                headerWriter.WriteBytesUInt32(24, true);

                _ = headerWriter.BaseStream.Position += 4;
                headerWriter.WriteBytesUInt32(0, true);
                headerWriter.WriteBytesUInt32(MipSize, true);
            }
        }

        private void OkBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void IMGBLoadForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            AssignSettings();
        }
    }
}