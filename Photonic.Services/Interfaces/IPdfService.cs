namespace Photonic.Services.Interfaces
{
    public interface IPdfService
    {
        byte[]? GeneratePdfFromHtml(string html);
    }
}
