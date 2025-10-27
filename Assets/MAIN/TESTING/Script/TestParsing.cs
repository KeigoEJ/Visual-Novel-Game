using System.Collections.Generic;
using DIALOGUE;
using UnityEngine;

namespace TESTING
{
    public class TestParsing : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            SendFileToParse();
        }

        // Update is called once per frame
        void SendFileToParse()
        {
            List<string> lines = FileManager.ReadTextAsset("TestDialogue");

            foreach(string line in lines)
            {
                if (line == string.Empty)
                    continue;

                DIALOGUE_LINE dl = DialogueParser.Parse(line);
            }
        }
    }
}
