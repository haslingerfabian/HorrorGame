
namespace GeekGame.Input {

	public class JoystickRotate : JoystickMove
	{
        public static new JoystickRotate instance = null;

		void Awake() {
			if(instance != null) {
				Destroy(this.gameObject);
			} else {
				instance = this;
			}
		}

	}
}