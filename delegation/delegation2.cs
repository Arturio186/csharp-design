using System;
using System.Collections.Generic;
using System.Text;

namespace Delegates.Observers
{
	public class StackOperationsLogger
	{
		public StringBuilder Log = new StringBuilder();

		public void HandleEvent(object eventData)
		{
			Log.Append(eventData);
		}

		public void SubscribeOn<T>(ObservableStack<T> stack)
		{
			stack.Notify += HandleEvent;
		}

		public string GetLog()
		{
			return Log.ToString();
		}
	}

	public class ObservableStack<T>
	{
		private List<T> data = new List<T>();

		public event Action<StackEventData<T>> Notify;

		public void Push(T obj)
		{
			data.Add(obj);

			if (Notify != null)
				Notify(new StackEventData<T> { IsPushed = true, Value = obj });
		}

		public T Pop()
		{
			if (data.Count == 0)
				throw new InvalidOperationException();

			var result = data[data.Count - 1];

			if (Notify != null)
				Notify(new StackEventData<T> { IsPushed = false, Value = result });

			return result;
		}
	}
}