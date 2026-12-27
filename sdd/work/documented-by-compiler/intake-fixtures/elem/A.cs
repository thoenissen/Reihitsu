/// <summary>B</summary>
public class B { /// <summary>S</summary>
    public virtual void Stop() { }
    /// <summary>S</summary>
    public virtual void Go() { } }

/// <summary>C</summary>
public class C : B
{
    /// <INHERITDOC/>
    public int G<T>(int value) => 0;

    /// <INHERITDOC/>
    public override void Go() { }

    /// <INHERITDOC/>
    public void UpperM() { }

    /// <summary>Stops</summary>

    /// <inheritdoc/>
    public override void Stop() { }

    /// <summary>S</summary>
    /// <RETURNS></RETURNS>
    public int M() => 0;

    /// <summary>S</summary>
    /// <RETURNS>X</RETURNS>
    public void V() { }

    /// <summary>S</summary>
    /// <VALUE>Upper</VALUE>
    public int P => 0;

    /// <summary>S</summary>
    /// <RETURNS>Upper</RETURNS>
    public int L() => 0;

    /// <summary>S</summary>

    /// <param name="a"></param>
    public void E(int a) { }

    /// <summary>S</summary>

    /// <param>Later</param>
    public void F(int a) { }

    /// <summary>S</summary>

    /// <param name="z">Later</param>
    public void H(int a, int b) { }

    /// <summary>S</summary>

    /// <typeparam name="X"></typeparam>
    public void N<X>() { }

    /// <summary>S</summary>

    /// <returns></returns>
    public int L2() => 0;

    /// <summary>S</summary>

    /// <value>Later</value>
    public int P2 => 0;

    /// <summary>Saves <PlaceHolder/> c</summary>
    public void Save() { }
}
