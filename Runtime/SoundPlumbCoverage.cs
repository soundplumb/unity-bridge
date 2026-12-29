using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
using UnityEngine;
#endif

namespace SoundPlumb.UnityBridge
{
    public static class SoundPlumbCoverage
    {
        private static readonly object Gate = new object();
        private static readonly HashSet<string> Seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private static string _outputPath;
        private static bool _warnedWriteFailure;

        public static string OutputPath
        {
            get
            {
                lock (Gate)
                {
                    return _outputPath;
                }
            }
            set
            {
                lock (Gate)
                {
                    if (!string.Equals(_outputPath, value, StringComparison.Ordinal))
                    {
                        _outputPath = value;
                        Seen.Clear();
                    }
                }
            }
        }

#if DEVELOPMENT_BUILD || UNITY_EDITOR
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
        private static void InitEditorDefaultPath()
        {
            InitDefaultPath();
        }
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void InitDefaultPath()
        {
            lock (Gate)
            {
                Seen.Clear();
                if (string.IsNullOrEmpty(_outputPath))
                    _outputPath = Path.Combine(Application.persistentDataPath, "soundplumb_coverage.jsonl");
            }
        }
#endif

        private static string EscapeJson(string s)
        {
            var sb = new StringBuilder(s.Length + 8);
            foreach (var c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20)
                            sb.Append($"\\u{(int)c:x4}");
                        else
                            sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }

        [Conditional("DEVELOPMENT_BUILD"), Conditional("UNITY_EDITOR")]
        public static void LogEvent(string guidOrPath)
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            if (string.IsNullOrWhiteSpace(guidOrPath)) return;
            var value = guidOrPath.Trim();
            var line = Guid.TryParse(value, out var g)
                ? "{\"guid\":\"" + g.ToString("B") + "\"}\n"
                : "{\"path\":\"" + EscapeJson(value) + "\"}\n";
            lock (Gate)
            {
                var path = _outputPath;
                if (string.IsNullOrEmpty(path) || Seen.Contains(line)) return;
                try
                {
                    var dir = Path.GetDirectoryName(path);
                    if (!string.IsNullOrEmpty(dir))
                        Directory.CreateDirectory(dir);
                    using (var fs = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                    using (var writer = new StreamWriter(fs, new UTF8Encoding(false)))
                    {
                        writer.Write(line);
                    }
                    Seen.Add(line);
                }
                catch (Exception ex)
                {
                    if (!_warnedWriteFailure)
                    {
                        _warnedWriteFailure = true;
                        UnityEngine.Debug.LogWarning($"[SoundPlumbCoverage] Failed writing coverage log: {ex.Message}");
                    }
                }
            }
#endif
        }
    }
}
