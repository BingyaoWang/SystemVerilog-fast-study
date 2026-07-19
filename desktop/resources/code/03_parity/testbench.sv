module tb;
  logic [7:0] data;
  logic parity;
  integer i;
  dut u(data,parity);
  initial begin
    $dumpfile("wave.vcd");
    $dumpvars(0, tb);
    for(i=0;i<256;i=i+1) begin
      data=i; #1;
      if(parity !== ^data) $fatal(1, "data=%0h failed", data);
    end
    $display("SVSPRINT_PASS parity");
    $finish;
  end
endmodule
