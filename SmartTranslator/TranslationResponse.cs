using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartTranslator
{
    public class TranslationResponse
    {
        [JsonProperty("translatedText")]
        public string TranslatedText { get; set; }
    }
}
