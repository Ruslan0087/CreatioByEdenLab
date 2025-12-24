using DocumentFormat.OpenXml.Drawing.Wordprocessing;
using DocumentFormat.OpenXml.Packaging;
using Expertus.Creatio.Abstractions.Services;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Picture = DocumentFormat.OpenXml.Drawing.Pictures.Picture;

namespace Expertus.Creatio.Core.Services;

public class WordService : IWordService
{
    public async Task<byte[]?> ReplaceImageByTagAsync(Stream sourceFileStream, string imageTag, Stream imageStream)
    {
        SeekToBegin(sourceFileStream);
        using (var wordDocument = WordprocessingDocument.Open(sourceFileStream, true))
        {
            var document = wordDocument.MainDocumentPart?.Document;
            if (document is null)
            {
                return null;
            }

            var pictures = document.Descendants<Picture>()
                .Where(picture => GetPictureDocProperties(picture)?.Description == imageTag);
            foreach (var picture in pictures)
            {
                ReplaceImagePart(document.MainDocumentPart, picture, imageStream);
            }
        }

        return await ToByteArrayAsync(sourceFileStream);
    }

    private void ReplaceImagePart(MainDocumentPart mainDocumentPart, Picture picture, Stream imageStream)
    {
        if (picture.BlipFill?.Blip?.Embed is null)
        {
            return;
        }

        var newImage = mainDocumentPart.AddImagePart(ImagePartType.Png);
        SeekToBegin(imageStream);

        newImage.FeedData(imageStream);
        picture.BlipFill.Blip.Embed = mainDocumentPart.GetIdOfPart(newImage);

        var properties = GetPictureDocProperties(picture);
        properties!.Description = string.Empty;
    }

    private DocProperties? GetPictureDocProperties(Picture picture)
    {
        var parent = picture.Parent?.Parent?.Parent;
        return parent?.Descendants<DocProperties>().FirstOrDefault();
    }

    private async Task<byte[]> ToByteArrayAsync(Stream stream)
    {
        using var memoryStream = new MemoryStream();
        SeekToBegin(stream);

        await stream.CopyToAsync(memoryStream);
        return memoryStream.ToArray();
    }

    private void SeekToBegin(Stream stream)
    {
        if (stream.CanSeek)
        {
            stream.Seek(0, SeekOrigin.Begin);
        }
    }
}
