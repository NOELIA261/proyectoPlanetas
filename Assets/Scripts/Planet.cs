using UnityEngine;

public class Planet : MonoBehaviour

{

    public string PlanetName;
    public string description;

    [SerializeField] private float inclineDegrees = 23.4f;
    [SerializeField] private float rotationPeriodHours = 24f;
    [SerializeField] private Transform incline;
    [SerializeField] private Transform planet;
    public float animationHoursPerSecond = 1.0f;

    private void start()
    {

        incline.Rotate(0f, 0f, inclineDegrees);

    }
    private void update()
    {
        float speed = rotationPeriodHours * animationHoursPerSecond;
            planet.Rotate(0f, speed * Time.deltaTime, 0f);
    }


}
