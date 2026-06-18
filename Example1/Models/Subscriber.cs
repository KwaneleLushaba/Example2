using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Remoting.Messaging;

namespace Example1.Models
{
	public class Subscriber
	{
		[Key]
		[Required]
		public int Subscriber_ID { get; set; }
		[Required]
		public string Subscriber_Name { get; set; }
		[Required]
		public string Subscriber_Email { get; set; }
		[Required]
		public int MonthsSubcribed { get; set; }
		public double SubscriptionFee { get; set; }
		public Package Package { get; set; }
		public int Package_ID { get; set; }
		public string getPackageName()
		{
			HRDBContext Db = new HRDBContext();
			var PName = (from P in Db.Package
						 where P.Package_ID == Package_ID
						 select P.Package_Name).Single();
			return PName;
		}
		public double CalcSubscriptionFee()
		{
			double SubscriptionFee = 0;
			if (getPackageName() == "Standard")
			{
				SubscriptionFee = MonthsSubcribed * 80;
			}
			else if(getPackageName()=="Premium")
			{
				SubscriptionFee = MonthsSubcribed * 150;

			}
			return SubscriptionFee;

		}

	}
}