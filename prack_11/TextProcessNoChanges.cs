using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace prack_11
{
    internal class TextProcessNoChanges : ITextProcessor
    {
        public string ProcessText(string text)
        {
            return text;
        }
    }
}
