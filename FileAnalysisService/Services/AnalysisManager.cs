using System.Text;
using Common.Models;
using FileAnalysisService.Data;
using FileAnalysisService.Models;

namespace FileAnalysisService.Services;

public class AnalysisManager
{
    private readonly AnalysisDbContext _db;
    private readonly string _storagePath;

    public AnalysisManager(AnalysisDbContext db, IConfiguration config)
    {
        _db = db;
        _storagePath = config["StoragePath"] ?? "./analysis";
        Directory.CreateDirectory(_storagePath);
    }

    public async Task<FileAnalysisResult> AnalyzeAsync(Guid fileId, byte[] content)
    {
        var text = Encoding.UTF8.GetString(content);
        var entity = new AnalysisEntity
        {
            Id = fileId,
            Location = Path.Combine(_storagePath, fileId.ToString()),
            WordCount = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length,
            ParagraphCount = text.Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries).Length,
            CharacterCount = text.Length,
            WordCloudImageLocation = Path.Combine(_storagePath, Guid.NewGuid() + ".svg")
        };

        await File.WriteAllBytesAsync(entity.Location, content);
        await File.WriteAllTextAsync(entity.WordCloudImageLocation, WordCloudRenderer.Render(text));
        _db.Analyses.Add(entity);
        await _db.SaveChangesAsync();
        return ToResult(entity);
    }

    public async Task<FileAnalysisResult?> GetAnalysisAsync(Guid id)
    {
        var entity = await _db.Analyses.FindAsync(id);
        return entity is null ? null : ToResult(entity);
    }

    public string RenderWordCloud(byte[] content) => WordCloudRenderer.Render(Encoding.UTF8.GetString(content));

    private static FileAnalysisResult ToResult(AnalysisEntity entity) => new()
    {
        Id = entity.Id,
        Location = entity.Location,
        WordCount = entity.WordCount,
        ParagraphCount = entity.ParagraphCount,
        CharacterCount = entity.CharacterCount,
        WordCloudImageLocation = entity.WordCloudImageLocation
    };
}
