using System;
using System.Collections.Generic;
using System.Text;

namespace prack_11
{
    internal class ProcessAddDate : ITextProcessor
    {
        public string ProcessText(string text)
        {
            string resProcessText = _process.ProcessText(text);
            string resProcessAddDate = $"{resProcessText}" + Environment.NewLine + DateTime.Now;
            return resProcessAddDate;
        }

        ITextProcessor _process;
        public ProcessAddDate(ITextProcessor process)
        {
            _process = process;
        }
    }
}
