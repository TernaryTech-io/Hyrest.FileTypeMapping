using HeyRed.Mime;

namespace HyRest.FileTypeMapping
{
    /// <summary>Maps OnBase file type ids to MIME types and file extensions, and back.</summary>
    public static class FileTypeMap
    {
        private static readonly FileTypeEntryCollection _entries = FileTypeMappingUtility.GetEntries();

        /// <summary>The MIME type of an OnBase file type, or <see langword="null"/> if it is not known.</summary>
        public static string? GetMimeType(long fileTypeId) =>
            TryGetMimeType(fileTypeId, out string mime) ? mime : null;

        /// <summary>The MIME type for a file extension, with or without the leading dot, or <see langword="null"/> if it is not known.</summary>
        public static string? GetMimeType(string extension)
            => TryGetMimeType(extension, out string ext) ? ext : null;       
        /// <summary>The usual file extension of an OnBase file type, or <see langword="null"/> if it is not known.</summary>
        public static string? GetExtension(long fileTypeId) =>
            TryGetExtension(fileTypeId, out string ext) ? ext : null;

        /// <summary>The usual file extension for a MIME type, or <see langword="null"/> if it is not known.</summary>
        public static string? GetExtension(string mimetype)
            => TryGetExtension(mimetype, out string ext) ? ext : null;         

        /// <summary>The OnBase file type id for a MIME type, or <see langword="null"/> if none matches.</summary>
        public static long? GetFileTypeFromMimeType(string mimetype) =>
            TryGetFileTypeFromMimeType(mimetype, out long id) ? id : null;

        /// <summary>The OnBase file type id for a file extension, or <see langword="null"/> if none matches.</summary>
        public static long? GetFileTypeFromExtension(string extension) =>
            TryGetFileTypeFromExtension(extension, out long id) ? id : null;

        /// <summary>Looks up the MIME type of an OnBase file type; <paramref name="mimetype"/> is empty when this returns <see langword="false"/>.</summary>
        public static bool TryGetMimeType(long fileTypeId, out string mimetype)
        {
            mimetype = string.Empty;
            if (_entries.TryGetByFileTypeId(fileTypeId, out var e))
            {
                mimetype = e.MimeType;
                return true;
            }
            return false;
        }

        /// <summary>Looks up the MIME type for a file extension; <paramref name="mimetype"/> is empty when this returns <see langword="false"/>.</summary>
        public static bool TryGetMimeType(string extension, out string mimetype)
        {
            mimetype = string.Empty;
            extension = extension.Replace(".", "");
            if (_entries.TryGetByExtension(extension, out var e))
            {
                mimetype = e.MimeType;
                return true;
            }
            else
            {
                var fallback = MimeTypesMap.GetMimeType(extension);
                if (fallback != null)            
                {
                    mimetype = fallback;
                    return true;
                }                
            }
            return false;
        }

        /// <summary>Looks up the usual extension of an OnBase file type; <paramref name="extension"/> is empty when this returns <see langword="false"/>.</summary>
        public static bool TryGetExtension(long fileTypeId, out string extension)
        {
            extension = string.Empty;
            if (_entries.TryGetByFileTypeId(fileTypeId, out var e))
            {
                extension = e.Extension;
                return true;
            }
            return false;
        }

        /// <summary>Looks up the usual extension for a MIME type; <paramref name="extension"/> is empty when this returns <see langword="false"/>.</summary>
        public static bool TryGetExtension(string mimeType, out string extension)
        {
            extension = string.Empty;
            if (_entries.TryGetByMimeType(mimeType, out var e))
            {
                extension = e.Extension;
                return true;
            }
            else
            {
                var fallback = MimeTypesMap.GetExtension(mimeType);
                if(fallback != null)
                {
                    extension = fallback;
                    return true;
                }
            }
            return false;
        }

        /// <summary>Looks up the OnBase file type id for a MIME type.</summary>
        public static bool TryGetFileTypeFromMimeType(string mimeType, out long fileTypeId)
        {
            fileTypeId = -1;
            if (_entries.TryGetByMimeType(mimeType, out var e))
            {
                fileTypeId = e.FileTypeId;
                return true;
            }
            return false;
        }

        /// <summary>Looks up the OnBase file type id for a file extension.</summary>
        public static bool TryGetFileTypeFromExtension(string extension, out long fileTypeId)
        {
            fileTypeId = -1;
            extension = extension.Replace(".", "");
            if (_entries.TryGetByExtension(extension, out var e))
            {
                fileTypeId = e.FileTypeId;
                return true;
            }
            return false;
        }
    }
}