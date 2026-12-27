/// <summary>S</summary>
// c
/// <remarks>R</remarks>
public class Dropped { }

/// <summary>a & b</summary>
public class Malformed { }

/// <Summary>Upper</Summary>
public class Upper { }

/// <INHERITDOC/>
public class UpperInherit { }

/// <x:summary xmlns:x="urn:x">P</x:summary>
public class Prefixed { }

/// <summary xmlns="urn:x">P</summary>
public class DefaultNs { }

/// <summary>S</summary>
public partial class P { }

public partial class P { }

/// <remarks>R</remarks>
public partial class P { }

public partial class Q { }

public partial class Q { }

/// <summary></summary>
// c
/// <remarks>R</remarks>
public class E1 { }

/// <Summary></Summary>
public class E2 { }

/// <x:summary xmlns:x="urn:x"></x:summary>
public class E3 { }

/// <summary></summary> a & b
public class E4 { }
