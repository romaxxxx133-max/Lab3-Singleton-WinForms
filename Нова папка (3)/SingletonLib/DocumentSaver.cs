using System;
using System.IO;

namespace SingletonLib
{
    public sealed class DocumentSaver
    {
        private static readonly Lazy<DocumentSaver> _instance =
            new Lazy<DocumentSaver>(() => new DocumentSaver());

        public static DocumentSaver Instance => _instance.Value;

        private readonly string _docsFolder;

        private DocumentSaver()
        {
            _docsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "docs");
            Directory.CreateDirectory(_docsFolder);
        }

        public string Save(string fileName, string content)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                fileName = "doc.txt";

            var path = Path.Combine(_docsFolder, fileName);
            File.WriteAllText(path, content);

            Logger.Instance.Log("DOC SAVED: " + path);
            return path;
        }
    }
}
