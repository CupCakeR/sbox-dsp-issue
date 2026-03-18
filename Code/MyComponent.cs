
public sealed class SoundPlayer : Component
{
	[Property] public SoundEvent Sound { get; set; }

	protected override void OnFixedUpdate()
	{
		if ( !Input.Pressed( "Attack1" ) )
		{
			return;
		}

		GameObject.PlaySound( Sound );
	}
}
