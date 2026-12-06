// SimpleJSON by Bunny83 (MIT), first published version (github.com/Bunny83/SimpleJSON, commit b739fdd, 2014),
// as embedded by ootii in com.ootii.Utilities. Chapter Two's stubs match its type and member list.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace com.ootii.Utilities
{
    public static class JSON
    {
        public static JSONNode Parse(string aJSON)
        {
            return JSONNode.Parse(aJSON);
        }
    }
}
