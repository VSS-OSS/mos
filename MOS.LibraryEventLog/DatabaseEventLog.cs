using System;
using System.Collections.Concurrent;

namespace MOS.LibraryEventLog
{
    public class DatabaseEventLog
    {
        private static readonly ConcurrentDictionary<EventLog.LanguageEnum, ConcurrentDictionary<EventLog.Enum, EventLog>> dicMultiLanguage
            = new ConcurrentDictionary<EventLog.LanguageEnum, ConcurrentDictionary<EventLog.Enum, EventLog>>();

        public static EventLog Get(string languageName, EventLog.Enum enumBC)
        {
            EventLog.LanguageEnum languageEnum = EventLog.GetLanguageEnum(languageName);
            ConcurrentDictionary<EventLog.Enum, EventLog> dic = dicMultiLanguage.GetOrAdd(languageEnum, k => new ConcurrentDictionary<EventLog.Enum, EventLog>());
            return dic.GetOrAdd(enumBC, k => new EventLog(languageEnum, k));
        }
    }
}
