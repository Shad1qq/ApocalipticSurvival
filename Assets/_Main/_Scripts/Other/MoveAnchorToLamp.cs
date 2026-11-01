using UnityEngine;

public class MoveAnchorToLamp : MonoBehaviour
{
    [SerializeField] private ConfigurableJoint lampJoint;
    [SerializeField] private Transform handPoint;

    private void Start()
    {
        lampJoint.autoConfigureConnectedAnchor = false;
        UpdateAnchor();
    }

    private void FixedUpdate()
    {
        UpdateAnchor();
    }

    private void UpdateAnchor()
    {
        Rigidbody playerBody = lampJoint.connectedBody;

        lampJoint.connectedAnchor =
            playerBody.transform.InverseTransformPoint(
                handPoint.position);
    }
}