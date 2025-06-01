using UnityEngine;



namespace Board
{
    public class PieceObjcetFactory : MonoBehaviour
    {
        [SerializeField]
        private GameObject prefab = null;

        public GameObject create(IEntity entity)
        {
            return ViewLocator.object_factory.create(prefab, entity);
        }
    }
}
