using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class RedDotChecker
{
    public eRedDotdCheckValue[] Checker = null;

    public RedDotChecker()
    {
        SetChcker();
    }

    public bool IsContainCheckValue(eRedDotdCheckValue InValue)
    {
        if(null != Checker)
        {
            for (int i = 0; i < Checker.Length; ++i)
            {
                if (Checker[i] == InValue)
                {
                    return true;
                }
            }
        }

        return false;
    }


    protected abstract void SetChcker();
    public abstract bool CheckForUpdate(UIRedDotBinder InBinder);
}
