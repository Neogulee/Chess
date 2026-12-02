using UnityEngine;


namespace Board
{
    // The class name must match the file name for Unity to bind the component.
    public class PieceObjectFactory : MonoBehaviour
    {
        [SerializeField]
        private GameObject prefab = null;

        public GameObject create(IEntity entity)
        {
            return ViewLocator.object_factory.create(prefab, entity);
        }
    }
}
