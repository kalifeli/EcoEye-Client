using System;

[Serializable]
public class NearMessage
{
    public string type;
    public string content;

    public NearMessage() {}

    public NearMessage(string type, string content)
    {
        this.type = type;
        this.content = content ?? "";
    }
}