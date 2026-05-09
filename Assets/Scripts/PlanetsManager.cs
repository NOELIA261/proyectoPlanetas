using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class PlanetsManager : MonoBehaviour
{
    private ARTrackedImageManager mImageManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        mImageManager = FindAnyObjectByType<ARTrackedImageManager>();       
    }

    public void OnEnable()
    { 
        mImageManager.trackedImagesChanged += OnImageChanged;
    }

    public void OnDisable()
    {
        mImageManager.trackedImagesChanged -= OnImageChanged;
    }

    public void OnImageChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach(ARTrackedImage image in args.added)
        {
            InstantiatePlanet(image);
        }
    }

    void InstantiatePlanet(ARTrackedImage image)
    {
        string name = image.referenceImage.name.Split('-')[0];
        if (image.transform.childCount == 0)
        {
            Debug.Log("Instanciando planeta: " + name);
            GameObject planetPrefab = Resources.Load<GameObject>($"prefabs/{name} Prefab");
            GameObject planet = Instantiate(planetPrefab);
            planet.transform.SetParent(image.transform, false);
        }
        else
        {
            Debug.Log($"{name} ya esta instanciado");
        }
    }
}
