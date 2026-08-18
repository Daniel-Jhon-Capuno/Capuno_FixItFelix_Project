using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;

namespace Capuno_FixItFelix_Project.Models
{
    // A file attached to a Reply (e.g. a customer attaching a screenshot of an error).
    [Table("Attachments")]
    public class Attachment
    {
        // ---------- Fields / Properties ----------

        [Key]
        public int AttachmentId { get; set; }

        [Required]
        public int ReplyId { get; set; }

        [Required, MaxLength(200)]
        public string FileName { get; set; }

        [Required, MaxLength(300)]
        public string FilePath { get; set; }

        public long FileSizeBytes { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        [ForeignKey(nameof(ReplyId))]
        public virtual Reply Reply { get; set; }

        // ---------- Behaviors / Methods ----------

        public string GetFileExtension() => Path.GetExtension(FileName);

        public bool IsImage()
        {
            var ext = GetFileExtension().ToLower();
            return ext is ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp";
        }

        public string GetReadableSize()
        {
            if (FileSizeBytes < 1024) return $"{FileSizeBytes} B";
            if (FileSizeBytes < 1024 * 1024) return $"{FileSizeBytes / 1024.0:F1} KB";
            return $"{FileSizeBytes / (1024.0 * 1024.0):F1} MB";
        }
    }
}
