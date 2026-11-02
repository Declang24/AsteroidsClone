using UnityEngine;


[CreateAssetMenu]
public class FloatSO : ScriptableObject
{
	[SerializeField] private float _value;
	[SerializeField] private float _highestValue;

	public float Value // Currently for current score
	{
		get { return _value; }
		set { _value = value; }
	}

	public float HighestValue
	{
		get { return _highestValue; }
	}

	public void IncrementFloat(float amountIn)
	{
		_value += amountIn;

		if (_value > _highestValue)
		{
			_highestValue = _value;
		}
	}

	public void ResetFloat()
	{
		_value = 0f;
	}

}
