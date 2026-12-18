using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace prack_11
{
    public class NoteSaveFacade
    {
        public void Save(string text, string path, bool deleteProbel, bool addDate)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            ITextProcessor textProcessor = new TextProcessNoChanges();
            string normalText = "";
            if (deleteProbel)
            {
                textProcessor = new ProcessDeleteProbel(textProcessor);
            }
            if (addDate)
            {
                textProcessor = new ProcessAddDate(textProcessor);
            }

            normalText = textProcessor.ProcessText(text);
            

            File.WriteAllText(path, normalText);
        }
    }
}
