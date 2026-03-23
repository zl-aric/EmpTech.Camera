namespace EmpTech.PhotoStore.Implementations.CSJ;

public class BZLB
{
    public int bzlx = 1;

    public BZLB(string ishx, string ishz, string isjg, string isforeigner = "0", string other = "0")
    {
        if (other == "1")
        {
            this.bzlx = 9;
        }
        else if (isforeigner == "1")
        {
            this.bzlx = 8;
        }
        else
        {
            if (((ishx == "1") && (ishz == "0")) && (isjg == "0"))
            {
                this.bzlx = 2;
            }

            if (((ishx == "1") && (ishz == "1")) && (isjg == "0"))
            {
                this.bzlx = 4;
            }

            if (((ishx == "1") && (ishz == "0")) && (isjg == "1"))
            {
                this.bzlx = 6;
            }

            if (((ishx == "1") && (ishz == "1")) && (isjg == "1"))
            {
                this.bzlx = 7;
            }

            if (((ishx == "0") && (ishz == "1")) && (isjg == "0"))
            {
                this.bzlx = 1;
            }

            if (((ishx == "0") && (ishz == "1")) && (isjg == "1"))
            {
                this.bzlx = 5;
            }

            if (((ishx == "0") && (ishz == "0")) && (isjg == "1"))
            {
                this.bzlx = 3;
            }
        }
    }

    public string GetBZLXMC()
    {
        return this.bzlx switch
        {
            1 => "办理身份证",
            2 => "办理出入境证件",
            3 => "办理驾驶证",
            4 => "办理居民身份证、出入境证件",
            5 => "办理居民身份证、驾驶证",
            6 => "办理出入境证件、驾驶证",
            7 => "办理居民身份证、出入境证件、驾驶证",
            8 => "办理境外人员证件",
            9 => "办理其他证件",
            _ => "办理身份证"
        };
    }
}