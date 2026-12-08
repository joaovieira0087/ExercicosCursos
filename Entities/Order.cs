class Order
{
    public int Id { get; set; }
    public DateTime MomentoPedido { get; set; }
    public OrderStatus Status { get; set; }

    public override string ToString()
    {
        return Id +
        ", " +
        MomentoPedido +
        ", " +
        Status;
    }
}