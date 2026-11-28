namespace FreelanceRate;
public record Plan(double Income=60000,double Expenses=9600,double Tax=25,double Reserve=10,double Weeks=46,double Hours=40,double Utilization=65);
public record Result(double Revenue,double Billable,double Rate,double Tax,double Reserve,double Minimum);
public static class RateEngine {
 public static Result Calculate(Plan p) {
  if(new[]{p.Income,p.Expenses,p.Tax,p.Reserve,p.Weeks,p.Hours,p.Utilization}.Any(x=>!double.IsFinite(x)) || p.Income<0 || p.Expenses<0 || p.Tax<0 || p.Tax>=100 || p.Reserve<0 || p.Reserve>=100 || p.Weeks<=0 || p.Weeks>52 || p.Hours<=0 || p.Hours>168 || p.Utilization<=0 || p.Utilization>100) throw new ArgumentException("Enter valid positive working time, nonnegative costs and rates within their limits.");
  double gross=p.Income/(1-p.Tax/100), min=gross+p.Expenses, revenue=min/(1-p.Reserve/100), bill=p.Weeks*p.Hours*p.Utilization/100;
  var r=new Result(revenue,bill,revenue/bill,gross-p.Income,revenue*p.Reserve/100,min/bill);
  if(!double.IsFinite(r.Rate)||!double.IsFinite(r.Revenue)) throw new ArgumentException("Values exceed supported calculation range."); return r;
 }
}
