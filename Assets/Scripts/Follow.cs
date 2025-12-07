using UnityEngine;

public class Follow : MonoBehaviour
{
    public Transform player;
    public float smoothNess = 2f;

    // Update is called once per frame
    void Update()
    {
        if (FindObjectOfType<Player>() == null)
        {
            return;
        }   
        // Tính toán vị trí mục tiêu, chỉ thay đổi x của đối tượng
        Vector3 targetPos = new Vector3(player.position.x, transform.position.y, transform.position.z);

        // Cập nhật vị trí của đối tượng, sử dụng Vector3.Lerp để làm mượt chuyển động
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothNess * Time.deltaTime);
    }
}

