namespace Expertus.Creatio.Data.PrintForms;

public class PrintFormData
{
    public string Caption { get; private set; }
    public byte[] Data { get; private set; }
    public string Format { get; private set; }

    public PrintFormData(string caption, byte[] data, string format)
    {
        Caption = caption;
        Data = data;
        Format = format;
    }
}
