using Android;
using Android.Views;
using Android.Widget;
using AndroidX.Fragment.App;
using Fragment = AndroidX.Fragment.App.Fragment;

namespace AAD_Labwork2._5
{
	public class SecondFragment : Fragment
	{
		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			// Загружаем разметку для этого фрагмента
			View view = inflater.Inflate(Resource.Layout.fragment_second, container, false);

			// Находим кнопку во фрагменте и добавляем обработчик
			var actionButton = view.FindViewById<Button>(Resource.Id.actionButton);
			actionButton.Click += (sender, e) => {
				Toast.MakeText(Context, "Кнопка во втором фрагменте нажата!", ToastLength.Short).Show();
			};

			return view;
		}
	}
}