// DictionaryService.asmx.cs
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace ThaiLearning.WebServiceApp
{
    [WebService(Namespace = "http://thai-learning.local/",
                Description = "Thai-English dictionary with online translation + local DB")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class DictionaryService : WebService
    {
        [WebMethod(Description = "Translate a word or phrase")]
        public TranslationResult Translate(string query, string direction)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new TranslationResult { Success = false, Message = "Please enter a search term." };

            try
            {
                var result = new TranslationResult { Success = true, Entries = new List<DictEntry>(), Translations = new List<string>() };

                // --- Part 1: Online translation via MyMemory API (synchronous WebClient) ---
                try
                {
                    string langPair = direction == "en-th" ? "en|th" : "th|en";
                    string apiUrl = "https://api.mymemory.translated.net/get?q=" +
                                    Uri.EscapeDataString(query.Trim()) +
                                    "&langpair=" + Uri.EscapeDataString(langPair);

                    using (var wc = new WebClient())
                    {
                        wc.Encoding = Encoding.UTF8;
                        string json = wc.DownloadString(apiUrl);
                        var serializer = new JavaScriptSerializer();
                        var root = serializer.Deserialize<Dictionary<string, object>>(json);

                        if (root != null && root.ContainsKey("responseData"))
                        {
                            var responseData = (Dictionary<string, object>)root["responseData"];
                            string translatedText = responseData.ContainsKey("translatedText")
                                ? responseData["translatedText"]?.ToString() : null;

                            if (!string.IsNullOrEmpty(translatedText) &&
                                !translatedText.Equals(query.Trim(), StringComparison.OrdinalIgnoreCase))
                            {
                                var onlineEntry = new DictEntry
                                {
                                    Word = direction == "en-th" ? translatedText : query.Trim(),
                                    PartOfSpeech = "🌐 Online Translation",
                                    IPA = new List<string>(),
                                    Definitions = new List<string>()
                                };
                                if (direction == "en-th")
                                    onlineEntry.Definitions.Add(query.Trim() + " → " + translatedText);
                                else
                                    onlineEntry.Definitions.Add(query.Trim() + " → " + translatedText);

                                result.Entries.Add(onlineEntry);
                                result.Translations.Add(translatedText);
                            }
                        }

                        // Also extract matches array if present
                        if (root != null && root.ContainsKey("matches"))
                        {
                            object[] matches = (object[])root["matches"];
                            int count = 0;
                            foreach (Dictionary<string, object> match in matches)
                            {
                                if (count >= 5) break; // Limit to 5 additional matches
                                string seg = match.ContainsKey("segment") ? match["segment"]?.ToString() : "";
                                string trans = match.ContainsKey("translation") ? match["translation"]?.ToString() : "";
                                if (!string.IsNullOrEmpty(seg) && !string.IsNullOrEmpty(trans) &&
                                    !trans.Equals(seg, StringComparison.OrdinalIgnoreCase))
                                {
                                    var matchEntry = new DictEntry
                                    {
                                        Word = direction == "en-th" ? trans : seg,
                                        PartOfSpeech = "Translation Match",
                                        IPA = new List<string>(),
                                        Definitions = new List<string> { seg + " → " + trans }
                                    };
                                    result.Entries.Add(matchEntry);
                                    count++;
                                }
                            }
                        }
                    }
                }
                catch { /* Online failed, continue with local DB */ }

                // --- Part 2: Local DB lookup ---
                try
                {
                    string localSql;
                    if (direction == "en-th")
                        localSql = "SELECT TOP 20 Thai, English, IPA, PartOfSpeech, Category FROM Dictionary WHERE English LIKE @q ORDER BY LEN(English)";
                    else if (direction == "th-en")
                        localSql = "SELECT TOP 20 Thai, English, IPA, PartOfSpeech, Category FROM Dictionary WHERE Thai LIKE @q ORDER BY LEN(Thai)";
                    else
                        return new TranslationResult { Success = false, Message = "Invalid direction." };

                    using (var conn = new SqlConnection(DbHelper.ConnectionString))
                    {
                        conn.Open();
                        using (var cmd = new SqlCommand(localSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@q", "%" + query.Trim() + "%");
                            using (var reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    var entry = new DictEntry
                                    {
                                        Word = reader["Thai"].ToString(),
                                        PartOfSpeech = (reader["PartOfSpeech"]?.ToString() ?? "") +
                                                       " [" + (reader["Category"]?.ToString() ?? "") + "]",
                                        IPA = new List<string>(),
                                        Definitions = new List<string>()
                                    };
                                    string ipa = reader["IPA"]?.ToString();
                                    if (!string.IsNullOrEmpty(ipa)) entry.IPA.Add(ipa);
                                    string english = reader["English"]?.ToString() ?? "";
                                    foreach (var def in english.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                                        entry.Definitions.Add(def.Trim());
                                    result.Entries.Add(entry);
                                }
                            }
                        }
                    }
                }
                catch { /* Local DB failed */ }

                if (result.Entries.Count == 0)
                {
                    result.Success = false;
                    result.Message = "No results found for '" + query + "'. Try a different word.";
                }

                return result;
            }
            catch (Exception ex)
            {
                return new TranslationResult { Success = false, Message = "Error: " + ex.Message };
            }
        }
    }

    [Serializable]
    public class TranslationResult
    {
        public bool Success;
        public string Message;
        public List<string> Translations;
        public List<DictEntry> Entries;
    }

    [Serializable]
    public class DictEntry
    {
        public string Word;
        public string PartOfSpeech;
        public List<string> IPA;
        public List<string> Definitions;
    }
}