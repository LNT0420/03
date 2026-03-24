using System;

public class Test
{
	private int _Mid;
	private int _Final;
	public Test(int Mid , int Final)
	{
		this.Mid = Mid;
		this.Final = Final;
	}

	public void SetMid(int Mid)
	{
		this.Mid = Mid;
	}
    public void SetFinal(int Mid)
    {
        this.Final = Final;
    }

	public int GetMid() 
	{
		return Mid;
	}

	public int GetFinal()
	{
		return _Final;
	}

	public double GetAVG()
	{
		return (Mid + Final) / 2.0;
	}

	~Test()
	{
		Console.WriteLine("解構了");
	}
}
