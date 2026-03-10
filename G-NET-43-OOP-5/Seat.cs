using System.Xml.Linq;
using Task;

public struct Seat
{
	public int number;
	public char row;

	public Seat(char row , int number)
	{
		this.row = row;
		this.number = number;
	}

    public Seat Clone() => new Seat(row,number);

}
