using System.IO;
using System.IO.Compression;

var root = Directory.GetCurrentDirectory();
var src = Path.Combine(root, @"krishna arts\KrishnaArtsDb.bak");
var dst = Path.Combine(root, @"DatabaseBackup\KrishnaArtsDb.bak");
var sourceDir = root;
var zipPath = Path.Combine(root, "KrishnaArts_FINAL_WithDB.zip");

// Copy the .bak file
if (File.Exists(src)) {
    File.Copy(src, dst, overwrite: true);
    Console.WriteLine("✅ Database backup copied to DatabaseBackup folder.");
} else {
    Console.WriteLine("❌ Source .bak not found: " + src);
}

// Create zip
if (File.Exists(zipPath)) File.Delete(zipPath);

using var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create);
foreach (var file in Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories)) {
    // Skip bin, obj, .vs, git, previous zips
    if (file.Contains(@"\bin\") || file.Contains(@"\obj\") || file.Contains(@"\.vs\") || 
        file.Contains(@"\.git\") || file.EndsWith(".zip")) continue;
    
    var relativePath = file.Substring(sourceDir.Length + 1);
    zip.CreateEntryFromFile(file, relativePath);
}

Console.WriteLine("✅ ZIP created: " + zipPath);
Console.WriteLine("Done!");
