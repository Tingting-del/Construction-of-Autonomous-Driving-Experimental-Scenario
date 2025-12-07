using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public static class InputSystemProcessorUtils
{
    public static List<string> ParseProcessors(string processorString)
    {
        List<string> result = new();
        if (string.IsNullOrEmpty(processorString))
        {
            return result;
        }
        string stream = string.Empty;
        int depth = 0;
        foreach (var c in processorString)
        {
            if (depth == 0 && ',' == c)
            {
                if (!string.IsNullOrEmpty(stream))
                {
                    result.Add(stream);
                }
                stream = string.Empty;
            }
            else
            {
                stream += c;
                if ('(' == c)
                {
                    depth++;
                }
                else if (')' == c)
                {
                    depth--;
                }
            }
        }
        if (!string.IsNullOrEmpty(stream))
        {
            result.Add(stream);
        }
        return result;
    }

    public static List<string> ProcessorList(this InputBinding input)
    {
        return ParseProcessors(input.processors);
    }

    public static List<string> OverrideProcessorList(this InputBinding input)
    {
        return ParseProcessors(input.overrideProcessors);
    }

    public static List<string> ProcessorList(this InputAction input)
    {
        return ParseProcessors(input.processors);
    }

}
