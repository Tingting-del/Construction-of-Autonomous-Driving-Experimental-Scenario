using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformResetter : MonoBehaviour
{
    public Transform[] transforms;

    public Transform origin;

    // 将 transforms 列表中所有 Transform 重置到 origin 处，保留与 referencedTransform 的相对变换
    public void ResetTransform(Transform referencedTransform)
    {
        for (int i = 0; i < transforms.Length; i++)
        {
            Quaternion rotation = Quaternion.Inverse(referencedTransform.rotation) * origin.rotation;
            Vector3 position = rotation * (transforms[i].position - referencedTransform.position);

            transforms[i].position = origin.position + position;
            transforms[i].rotation = transforms[i].rotation * rotation;
            if (transforms[i].TryGetComponent(out Rigidbody rb))
            {
                rb.velocity = rotation * rb.velocity;
                rb.angularVelocity = rotation * rb.angularVelocity;
            }
        }
    }
}
