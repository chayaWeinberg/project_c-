using System;
using System.IO;
using GatherUp.Core.interfaces;

namespace GatherUp.Infrastructure.Services
{
    // מימוש פשוט של שירות מייל ששומר הודעות לקובץ לטובת פיתוח/בדיקות
    public class FileEmailService : IEmailService
    {
        private readonly string _outFolder;

        public FileEmailService(string outFolder = "Emails")
        {
            _outFolder = outFolder;
            if (!Directory.Exists(_outFolder))
                Directory.CreateDirectory(_outFolder);
        }

        public void Send(string to, string subject, string body)
        {
            var fileName = $"email_{DateTime.Now:yyyyMMdd_HHmmss_fff}.txt";
            var path = Path.Combine(_outFolder, fileName);
            var content = $"To: {to}{Environment.NewLine}Subject: {subject}{Environment.NewLine}{Environment.NewLine}{body}";
            File.WriteAllText(path, content);
        }
    }
}