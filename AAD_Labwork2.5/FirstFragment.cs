using Android;
using Android.Views;
using Android.Widget;
using AndroidX.Fragment.App;

namespace AAD_Labwork2._5
{
	public class FirstFragment : AndroidX.Fragment.App.Fragment
	{
		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			// Загружаем разметку для этого фрагмента
			return inflater.Inflate(Resource.Layout.fragment_first, container, false);
		}
	}
}