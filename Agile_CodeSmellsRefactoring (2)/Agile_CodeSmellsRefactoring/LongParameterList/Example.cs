using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agile_CodeSmellsRefactoring.LongParameterList
{
    internal class Example
    {
        // TODO: ueberarbeiten Sie die Methoden bzgl. "Long Parameter List"
	public IEnumerable<Reservation> getReservations(DateTime dateFrom, DateTime dateTo, User user, int locationId, LocationType locationType, int customerId)
	{
		if (dateFrom.CompareTo(DateTime.Now) >= 0)
		{
			throw new Exception("dateFrom");
		}
		if (dateTo.CompareTo(DateTime.Now) <= 0)
		{
			throw new Exception("dateTo");
		}

		throw new Exception();
	}
	
	public IEnumerable<Reservation> getUpcomingReservations(DateTime dateFrom, DateTime dateTo, User user, int locationId, LocationType locationType)
	{
		if (dateFrom.CompareTo(DateTime.Now) >= 0)
		{
			throw new Exception("dateFrom");
		}
		if (dateTo.CompareTo(DateTime.Now) <= 0)
		{
			throw new Exception("dateTo");
		}

		throw new Exception();
	}

	private static Tuple<DateTime, DateTime> getReservationDateRange(DateTime dateFrom, DateTime dateTo, ReservationDefinition sd)
	{
		if (dateFrom.CompareTo(DateTime.Now) >= 0)
		{
			throw new Exception("dateFrom");
		}
		if (dateTo.CompareTo(DateTime.Now) <= 0)
		{
			throw new Exception("dateTo");
		}

		throw new Exception();
	}

	public  void createReservation(DateTime dateFrom, DateTime dateTo, int locationId)
	{
		if (dateFrom.CompareTo(DateTime.Now) >= 0)
		{
			throw new Exception("dateFrom");
		}
		if (dateTo.CompareTo(DateTime.Now) <= 0)
		{
			throw new Exception("dateTo");
		}

		throw new Exception();
	}
    }
}
