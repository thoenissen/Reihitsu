class C
{
    int N(int x)
    {
        return x;
    }
    int M(int x)
    {
        return N(x)switch
               {
                   _ => 0
               };
    }
}