using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls.Primitives;

namespace prack_11
{
    internal class ProcessDeleteProbel : ITextProcessor
    {

        public string ProcessText(string text)
        {
            string processText = _process.ProcessText(text);

            string normalText = "";
            for (int i = 0; i < processText.Length; i++)
            {
                if (i > 0 && processText[i] == ' ' && processText[i - 1] == ' ')
                {
                    continue;
                }

                normalText += processText[i];
            }

            return normalText;
        }

        ITextProcessor _process;
        public ProcessDeleteProbel(ITextProcessor process)
        {
            _process = process;
        }




       

    }
}
